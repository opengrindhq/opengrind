class Solution {
    public String smallestString(String s) {
        char[] chars = s.toCharArray();
        int n = chars.length;
        int start = 0;
        while (start < n && chars[start] == 'a') start++;
        if (start == n) {
            // Every letter is an a, so the last one is the cheapest to change, and it becomes a z.
            chars[n - 1] = 'z';
            return new String(chars);
        }
        for (int i = start; i < n && chars[i] != 'a'; i++) chars[i]--;
        return new String(chars);
    }
}
