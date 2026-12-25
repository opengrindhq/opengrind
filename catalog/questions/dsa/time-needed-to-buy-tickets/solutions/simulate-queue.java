import java.util.ArrayList;
import java.util.List;

class Solution {
    public int timeRequiredToBuy(int[] tickets, int k) {
        List<int[]> queue = new ArrayList<>();
        for (int i = 0; i < tickets.length; i++) {
            queue.add(new int[] {i, tickets[i]});
        }
        int head = 0;
        int seconds = 0;
        while (true) {
            int person = queue.get(head)[0];
            int left = queue.get(head)[1];
            head++;
            seconds++;
            if (person == k && left == 1) {
                return seconds;
            }
            if (left > 1) {
                queue.add(new int[] {person, left - 1});
            }
        }
    }
}
