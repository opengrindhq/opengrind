import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns every post and decides what each request may do. */
class Forum {
    private final Map<String, Post> posts = new LinkedHashMap<>();
    private final Map<String, Question> questions = new LinkedHashMap<>();
    private final Map<String, Integer> made = new HashMap<>();
    private final Votes votes = new Votes();
    private final Ranking ranking = new Ranking();

    private String nextId(String prefix) {
        int number = made.merge(prefix, 1, Integer::sum);
        return prefix + "-" + number;
    }

    Post askQuestion(String author, String title) {
        if (author.isEmpty() || title.isEmpty()) {
            return null;
        }
        Question question = new Question(nextId("Q"), author, title);
        posts.put(question.id, question);
        questions.put(question.id, question);
        return question;
    }

    Post answer(String author, String questionId, String body) {
        Question question = questions.get(questionId);
        if (question == null || author.isEmpty() || body.isEmpty()) {
            return null;
        }
        Post answer = new Post(nextId("A"), "answer", author, body, question.id);
        posts.put(answer.id, answer);
        question.answers.add(answer);
        return answer;
    }

    Post comment(String author, String parentId, String body) {
        Post parent = posts.get(parentId);
        if (parent == null || parent.kind.equals("comment") || author.isEmpty() || body.isEmpty()) {
            return null;
        }
        Post comment = new Post(nextId("C"), "comment", author, body, parent.id);
        posts.put(comment.id, comment);
        parent.comments.add(comment);
        return comment;
    }

    List<Post> answersOf(String questionId) {
        Question question = questions.get(questionId);
        return question == null ? new ArrayList<>() : new ArrayList<>(question.answers);
    }

    List<Post> rankedAnswersOf(String questionId) {
        Question question = questions.get(questionId);
        return question == null ? new ArrayList<>() : ranking.rank(question, votes);
    }

    List<Post> commentsOf(String postId) {
        Post post = posts.get(postId);
        return post == null ? new ArrayList<>() : new ArrayList<>(post.comments);
    }

    boolean vote(String user, String postId, int value) {
        Post post = posts.get(postId);
        if (post == null || user.isEmpty() || (value != 1 && value != -1) || post.author.equals(user)) {
            return false;
        }
        return votes.cast(user, postId, value);
    }

    boolean unvote(String user, String postId) {
        return votes.retract(user, postId);
    }

    int score(String postId) {
        return votes.score(postId);
    }

    boolean accept(String user, String answerId) {
        Post answer = posts.get(answerId);
        if (answer == null || !answer.kind.equals("answer") || user.isEmpty()) {
            return false;
        }
        Question question = questions.get(answer.parent);
        if (!question.author.equals(user) || question.accepted == answer) {
            return false;
        }
        question.accepted = answer;
        return true;
    }
}
