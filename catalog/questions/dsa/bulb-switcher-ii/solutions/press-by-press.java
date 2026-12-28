import java.util.HashSet;
import java.util.Set;

class Solution {
    private boolean flips(int button, int bulb) {
        if (button == 1) return true;
        if (button == 2) return bulb % 2 == 0;
        if (button == 3) return bulb % 2 == 1;
        return bulb % 3 == 1;
    }

    private String press(String pattern, boolean[] row) {
        char[] result = pattern.toCharArray();
        for (int bulb = 0; bulb < result.length; bulb++) {
            if (row[bulb]) result[bulb] = result[bulb] == '1' ? '0' : '1';
        }
        return new String(result);
    }

    public int flipLights(int n, int presses) {
        boolean[][] wiring = new boolean[4][n]; // one row for each button: does it flip each bulb?
        for (int button = 1; button <= 4; button++) {
            for (int bulb = 1; bulb <= n; bulb++) wiring[button - 1][bulb - 1] = flips(button, bulb);
        }

        Set<String> reached = new HashSet<>();
        reached.add("1".repeat(n)); // 1 is on, 0 is off
        for (int count = 1; count <= presses; count++) {
            Set<String> before = reached;
            reached = new HashSet<>();
            for (String pattern : before) {
                // A set keeps each pattern once, however many ways lead to it.
                for (boolean[] row : wiring) reached.add(press(pattern, row));
            }
        }
        return reached.size();
    }
}
