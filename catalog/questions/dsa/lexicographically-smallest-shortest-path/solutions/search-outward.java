import java.util.ArrayDeque;
import java.util.HashSet;
import java.util.Set;

class Solution {
    private static final char[] LETTERS = {'E', 'N', 'S', 'W'};
    private static final int[] DX = {1, 0, 0, -1};
    private static final int[] DY = {0, 1, -1, 0};

    private static int[] endOf(String route) {
        int x = 0, y = 0;
        for (int i = 0; i < route.length(); i++) {
            char m = route.charAt(i);
            if (m == 'E') x++;
            else if (m == 'W') x--;
            else if (m == 'N') y++;
            else y--;
        }
        return new int[] {x, y};
    }

    public String shortestRoute(String moves) {
        int[] finish = endOf(moves);
        ArrayDeque<String> waiting = new ArrayDeque<>();
        Set<String> found = new HashSet<>();
        waiting.add("");
        found.add("0,0");
        while (!waiting.isEmpty()) {
            String route = waiting.poll();
            int[] end = endOf(route);
            if (end[0] == finish[0] && end[1] == finish[1]) return route;
            for (int i = 0; i < 4; i++) {
                String cell = (end[0] + DX[i]) + "," + (end[1] + DY[i]);
                if (found.add(cell)) waiting.add(route + LETTERS[i]);
            }
        }
        return "";
    }
}
