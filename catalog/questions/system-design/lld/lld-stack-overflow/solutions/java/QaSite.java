import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class QaSite {
    private final Forum forum = new Forum();

    public QaSite() {
    }

    public String postQuestion(String author, String title) {
        return id(forum.askQuestion(author, title));
    }

    public String postAnswer(String author, String question, String body) {
        return id(forum.answer(author, question, body));
    }

    public List<String> answers(String question) {
        return ids(forum.answersOf(question));
    }

    public boolean vote(String user, String post, int value) {
        return forum.vote(user, post, value);
    }

    public boolean unvote(String user, String post) {
        return forum.unvote(user, post);
    }

    public int score(String post) {
        return forum.score(post);
    }

    public List<String> rankedAnswers(String question) {
        return ids(forum.rankedAnswersOf(question));
    }

    public boolean accept(String user, String answer) {
        return forum.accept(user, answer);
    }

    public String postComment(String author, String post, String body) {
        return id(forum.comment(author, post, body));
    }

    public List<String> comments(String post) {
        return ids(forum.commentsOf(post));
    }

    private static String id(Post post) {
        return post == null ? "" : post.id;
    }

    private static List<String> ids(List<Post> posts) {
        List<String> ids = new ArrayList<>();
        for (Post post : posts) {
            ids.add(post.id);
        }
        return ids;
    }
}
