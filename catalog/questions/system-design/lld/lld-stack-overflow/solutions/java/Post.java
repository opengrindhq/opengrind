import java.util.ArrayList;
import java.util.List;

/** Anything a user posts: a question, an answer or a comment. */
class Post {
    final String id;
    final String kind;
    final String author;
    final String text;
    final String parent;
    final List<Post> comments = new ArrayList<>();

    Post(String id, String kind, String author, String text, String parent) {
        this.id = id;
        this.kind = kind;
        this.author = author;
        this.text = text;
        this.parent = parent;
    }
}
