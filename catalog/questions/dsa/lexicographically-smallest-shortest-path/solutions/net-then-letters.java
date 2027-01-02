class Solution {
    public String shortestRoute(String moves) {
        int x = 0, y = 0;
        for (int i = 0; i < moves.length(); i++) {
            char m = moves.charAt(i);
            if (m == 'E') x++;
            else if (m == 'W') x--;
            else if (m == 'N') y++;
            else y--;
        }
        StringBuilder out = new StringBuilder();
        char[] letters = {'E', 'N', 'S', 'W'};
        int[] steps = {x, y, -y, -x};
        for (int i = 0; i < 4; i++) {
            int need = Math.max(steps[i], 0);
            for (int k = 0; k < need; k++) out.append(letters[i]);
        }
        return out.toString();
    }
}
