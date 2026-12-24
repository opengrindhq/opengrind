import java.util.*;

class Solution {
    public int shortestPathAllKeys(String[] grid) {
        int rows = grid.length, cols = grid[0].length();
        int[] start = null;
        TreeMap<Character, int[]> keyCells = new TreeMap<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                char ch = grid[r].charAt(c);
                if (ch == '@') {
                    start = new int[] {r, c};
                } else if (ch >= 'a' && ch <= 'z') {
                    keyCells.put(ch, new int[] {r, c});
                }
            }
        }
        char[] order = new char[keyCells.size()];
        int at = 0;
        for (char key : keyCells.keySet()) order[at++] = key;
        int best = -1;
        // Try every order of picking up the keys; walk to each key in turn with a plain search.
        do {
            int[] here = start;
            Set<Character> held = new HashSet<>();
            int total = 0;
            for (char key : order) {
                int steps = walk(grid, here, keyCells.get(key), held);
                if (steps == -1) {
                    total = -1;
                    break;
                }
                total += steps;
                held.add(key);
                here = keyCells.get(key);
            }
            if (total != -1 && (best == -1 || total < best)) best = total;
        } while (nextOrder(order));
        return best;
    }

    // Fewest steps from source to target, passing only locks whose keys are in held; -1 when there is no way.
    private int walk(String[] grid, int[] source, int[] target, Set<Character> held) {
        int rows = grid.length, cols = grid[0].length();
        int[][] dist = new int[rows][cols];
        for (int[] row : dist) Arrays.fill(row, -1);
        dist[source[0]][source[1]] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(source);
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            if (r == target[0] && c == target[1]) return dist[r][c];
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                char ch = grid[nr].charAt(nc);
                if (ch == '#') continue;
                if (ch >= 'A' && ch <= 'Z' && !held.contains(Character.toLowerCase(ch))) continue;
                if (dist[nr][nc] == -1) {
                    dist[nr][nc] = dist[r][c] + 1;
                    queue.add(new int[] {nr, nc});
                }
            }
        }
        return -1;
    }

    // Change order to the next one in alphabetical order; false when it was the last.
    private boolean nextOrder(char[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] > order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] < order[i]) j--;
        swap(order, i, j);
        for (int left = i + 1, right = order.length - 1; left < right; left++, right--) swap(order, left, right);
        return true;
    }

    private void swap(char[] order, int i, int j) {
        char kept = order[i];
        order[i] = order[j];
        order[j] = kept;
    }
}
