import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean canWin(String currentState) {
        int size = currentState.length();
        List<Integer> score = new ArrayList<>(List.of(0, 0));
        for (int n = 2; n <= size; n++) {
            boolean[] reachable = new boolean[128];
            for (int i = 0; i + 2 <= n; i++) {
                int rest = n - 2 - i;
                int left = score.get(i);
                int right = score.get(rest);
                int together = left ^ right;
                reachable[together] = true;
            }
            int value = 0;
            while (reachable[value]) value++;
            score.add(value);
        }

        int total = 0;
        int block = 0;
        for (char c : currentState.toCharArray()) {
            if (c == '+') {
                block++;
            } else {
                int worth = score.get(block);
                total ^= worth;
                block = 0;
            }
        }
        int worth = score.get(block);
        total ^= worth;
        return total != 0;
    }
}
