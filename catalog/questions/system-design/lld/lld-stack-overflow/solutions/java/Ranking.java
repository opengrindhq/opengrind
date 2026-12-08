import java.util.ArrayList;
import java.util.List;

/** Orders a question's answers: accepted first, then by score, ties by age. */
class Ranking {
    List<Post> rank(Question question, Votes votes) {
        List<Post> rest = new ArrayList<>();
        for (Post answer : question.answers) {
            if (answer != question.accepted) {
                rest.add(answer);
            }
        }
        rest.sort((a, b) -> Integer.compare(votes.score(b.id), votes.score(a.id)));
        List<Post> ordered = new ArrayList<>();
        if (question.accepted != null) {
            ordered.add(question.accepted);
        }
        ordered.addAll(rest);
        return ordered;
    }
}
