import java.util.ArrayList;
import java.util.List;

class ExamTracker {
    private final List<int[]> records = new ArrayList<>();

    public void record(int time, int score) {
        records.add(new int[] {time, score});
    }

    public int totalScore(int startTime, int endTime) {
        int total = 0;
        for (int[] entry : records) {
            int time = entry[0], score = entry[1];
            if (startTime <= time && time <= endTime) total += score;
        }
        return total;
    }
}
