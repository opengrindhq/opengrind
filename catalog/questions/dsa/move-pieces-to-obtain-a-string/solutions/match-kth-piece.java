import java.util.*;

class Solution {
    public boolean canChange(String start, String target) {
        int n = target.length();
        // The cells of start that hold a piece, from left to right.
        List<Integer> starts = new ArrayList<>();
        for (int idx = 0; idx < n; idx++) {
            if (start.charAt(idx) != '_') starts.add(idx);
        }
        for (int k = 0; k < starts.size(); k++) {
            int i = starts.get(k);
            // Scan target from the front for the piece with the same number.
            int seen = -1, j = -1;
            for (int idx = 0; idx < n; idx++) {
                if (target.charAt(idx) != '_') {
                    seen++;
                    if (seen == k) {
                        j = idx;
                        break;
                    }
                }
            }
            char piece = start.charAt(i);
            if (j == -1 || piece != target.charAt(j)) return false;
            // An L can only move left and an R can only move right.
            if (piece == 'L' && i < j) return false;
            if (piece == 'R' && i > j) return false;
        }
        int pieces = 0;
        for (int idx = 0; idx < n; idx++) {
            if (target.charAt(idx) != '_') pieces++;
        }
        return pieces == starts.size();
    }
}
