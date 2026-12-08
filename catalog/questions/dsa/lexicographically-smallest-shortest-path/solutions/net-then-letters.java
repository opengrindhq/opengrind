class Solution {
    public String shortestRoute(String moves) {
        int x = 0, y = 0;
        for (char m : moves.toCharArray()) {
            if (m == 'E') x++;
            else if (m == 'W') x--;
            else if (m == 'N') y++;
            else y--;
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < x; i++) out.append('E');
        for (int i = 0; i < y; i++) out.append('N');
        for (int i = 0; i < -y; i++) out.append('S');
        for (int i = 0; i < -x; i++) out.append('W');
        return out.toString();
    }
}
