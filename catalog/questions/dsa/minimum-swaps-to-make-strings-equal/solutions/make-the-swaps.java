import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minimumSwap(String s1, String s2) {
        char[] top = s1.toCharArray();
        char[] bottom = s2.toCharArray();
        List<Integer> xOverY = new ArrayList<>();
        List<Integer> yOverX = new ArrayList<>();
        for (int i = 0; i < top.length; i++) {
            if (top[i] == 'x' && bottom[i] == 'y') {
                xOverY.add(i);
            } else if (top[i] == 'y' && bottom[i] == 'x') {
                yOverX.add(i);
            }
        }
        if ((xOverY.size() + yOverX.size()) % 2 != 0) {
            return -1;
        }

        int swaps = 0;
        for (List<Integer> kind : List.of(xOverY, yOverX)) {
            for (int k = 1; k < kind.size(); k += 2) {
                int first = kind.get(k - 1);
                int second = kind.get(k);
                trade(top, first, bottom, second);
                swaps++;
            }
        }

        if (xOverY.size() % 2 != 0) {
            int first = xOverY.get(xOverY.size() - 1);
            int second = yOverX.get(yOverX.size() - 1);
            trade(top, first, bottom, first);
            swaps++;
            trade(top, first, bottom, second);
            swaps++;
        }
        return swaps;
    }

    private void trade(char[] top, int i, char[] bottom, int j) {
        char letter = top[i];
        top[i] = bottom[j];
        bottom[j] = letter;
    }
}
