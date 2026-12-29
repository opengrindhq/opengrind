import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int minSwaps(String s) {
        int n = s.length();
        int ones = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') ones++;
        }
        int best = -1;
        for (char first : new char[]{'0', '1'}) {
            // The alternating string of this length that starts with `first`.
            char other = (first == '0') ? '1' : '0';
            char[] target = new char[n];
            int targetOnes = 0;
            for (int i = 0; i < n; i++) {
                target[i] = (i % 2 == 0) ? first : other;
                if (target[i] == '1') targetOnes++;
            }
            // A swap never changes how many ones there are, so this form is out of reach.
            if (targetOnes != ones) continue;
            char[] row = s.toCharArray();
            Deque<Integer> onesToMove = new ArrayDeque<>();
            Deque<Integer> zerosToMove = new ArrayDeque<>();
            for (int i = 0; i < n; i++) {
                if (row[i] == '1' && target[i] == '0') onesToMove.push(i);
                if (row[i] == '0' && target[i] == '1') zerosToMove.push(i);
            }
            int swaps = 0;
            // Both lists have the same length, because the form has as many ones as s.
            while (!onesToMove.isEmpty()) {
                int i = onesToMove.pop();
                int j = zerosToMove.pop();
                char moved = row[i];
                row[i] = row[j];
                row[j] = moved;
                swaps++;
            }
            if (best < 0 || swaps < best) best = swaps;
        }
        return best;
    }
}
