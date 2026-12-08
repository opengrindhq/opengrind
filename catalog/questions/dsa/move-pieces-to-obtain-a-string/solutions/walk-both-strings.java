class Solution {
    public boolean canChange(String start, String target) {
        int n = start.length(), i = 0, j = 0;
        while (true) {
            while (i < n && start.charAt(i) == '_') i++;
            while (j < n && target.charAt(j) == '_') j++;
            if (i == n || j == n) return i == n && j == n;
            char c = start.charAt(i);
            if (c != target.charAt(j)) return false;
            if (c == 'L' && i < j) return false;
            if (c == 'R' && i > j) return false;
            i++;
            j++;
        }
    }
}
