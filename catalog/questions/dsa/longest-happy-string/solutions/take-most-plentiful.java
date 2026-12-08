class Solution {
    public String longestDiverseString(int a, int b, int c) {
        int[] counts = {a, b, c};
        char[] letters = {'a', 'b', 'c'};
        StringBuilder out = new StringBuilder();
        while (true) {
            Integer[] order = {0, 1, 2};
            Arrays.sort(order, (x, y) -> counts[y] - counts[x]);
            boolean placed = false;
            for (int i : order) {
                if (counts[i] == 0) continue;
                int n = out.length();
                if (n >= 2 && out.charAt(n - 1) == letters[i] && out.charAt(n - 2) == letters[i]) continue;
                out.append(letters[i]);
                counts[i]--;
                placed = true;
                break;
            }
            if (!placed) break;
        }
        return out.toString();
    }
}
