import java.util.ArrayList;
import java.util.List;

/** A post that keeps its answers and the one that was accepted. */
class Question extends Post {
    final List<Post> answers = new ArrayList<>();
    Post accepted = null;

    Question(String id, String author, String title) {
        super(id, "question", author, title, "");
    }
}
