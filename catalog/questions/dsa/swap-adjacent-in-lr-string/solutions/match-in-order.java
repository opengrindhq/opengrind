class Solution {
    public boolean canTransform(String start, String result) {
        int n = start.length();
        int i = 0, j = 0;
        while (true) {
            while (i < n && start.charAt(i) == 'X') i++;
            while (j < n && result.charAt(j) == 'X') j++;
            if (i == n || j == n) return i == n && j == n;
            char letter = start.charAt(i);
            if (letter != result.charAt(j)) return false;
            // An L can only move left and an R can only move right.
            if (letter == 'L' && i < j) return false;
            if (letter == 'R' && i > j) return false;
            i++;
            j++;
        }
    }
}
