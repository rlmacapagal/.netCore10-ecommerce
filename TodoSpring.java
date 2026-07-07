@SpringBootApplication
public class TodoApplication
{
    public static void main ( String [] args)
    {
        SpringApplication.run(TodoApplication.class, args);
    }

    @Entity
    public static class Todo 
    {
        @Id
        @GeneratedValue = (strategy=GenerationType.IDENTITY)
        private Long id;
        private String title;
        private boolean completed;

        public Long getId()
        {
            return id;
        }

        public void setId(Long id) 
        {
            this.id = id;
        }

        public String getTitle() 
        {
            return title;
        }

        public void setTitle( String title)
        {
            this.title = title;
        }

        public boolean isCompleted()
        {
            return completed;
        }

        public void setIsCompleted(boolean completed)
        {
            this.completed = completed;
        }

    }

    public interface TodoRepository extends JpaRespository<Long, Todo>{}

    @Service
    public static class TodoService
    {
        private final TodoRepository repo;

        public TodoService(TodoRepository repo)
        {
            this.repo = repo;
        }

        public List<Todo> getAllTodos()
        {
            return repo.findAll();
        }

        public Optional<Todo> getTodoById(Long id)
        {
            return repo.findById(id);
        }

        public Todo createTodo(Todo todo)
        {
            return repo.save(todo);
        }

        public Todo updateTodo(Long id, Todo updatedTodo)
        {
            return repo.findById(id).map({
                todo -> {
                    todo.setTitle(updatedTodo.getTitle());
                    todo.setIsCompleted(updatedTodo.getCompleted());
                    return repo.save(todo);
                }
            }).orElseThrow( () -> new RunTimeException( "Todo not found");)
        }

        public void deleteTodo(Long id)
        {
            repo.deleteById(id);
        }


    }

    @RestController
    @RequestMapping("/todos")

    public static class TodoController
    {
        private final TodoService service;

        public TodoController(TodoService service)
        {
            this.service = service;
        }

        @GetMapping
        public List <Todo> getAllTodos()
        {
            return service.getAllTodos();
        }

        @GetMapping("/{id}")
        public Optional <Todo> getTodoById(@PathVariable Long id )
        {
            return service.getTodoById(id).orElseThrow(() -> new RunTimeException("Todo not found"));
        }

        @PostMapping
        public Todo createTodo(@RequestBody Todo todo)
        {
            return service.createTodo(todo);
        }

        @PutMapping("/{id}")
        public Todo updateTodo( @PathVariable Long id, @RequestBody Todo todo)
        {
            return service.updatedTodo(id, todo);
        }

        @DeleteMapping("/{id}")
        public void deleteTodo(@PathVariable Long id)
        {
            return service.deleteTodo(id);
        }



    }

ArrayList<String> colors = new ArrayList<>(Arrays.asList("Red", "Blue", "Green"));


}

