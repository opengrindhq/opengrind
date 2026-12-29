class Solution {
    public int minRotations(String s) {
        int n = s.length();
        for (int turns = 1; turns <= n; turns++) {
            int same = 0;  // letters that agree, counted from the front
            while (same < n && s.charAt((same + turns) % n) == s.charAt(same)) same++;
            if (same == n) return turns;
        }
        return n;
    }
}
