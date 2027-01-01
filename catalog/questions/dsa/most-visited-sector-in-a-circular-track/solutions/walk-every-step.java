import java.util.Arrays;
import java.util.stream.IntStream;

class Solution {
    public int[] mostVisited(int n, int[] rounds) {
        int[] visits = new int[n + 1];
        int current = rounds[0];
        visits[current]++;
        for (int i = 1; i < rounds.length; i++) {
            int target = rounds[i];
            while (current != target) {
                current = current % n + 1;
                visits[current]++;
            }
        }
        int top = Arrays.stream(visits).max().getAsInt();
        return IntStream.rangeClosed(1, n).filter(sector -> visits[sector] == top).toArray();
    }
}
