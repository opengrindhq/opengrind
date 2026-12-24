class Solution {
    public String reverseStr(String s, int k) {
        char[] letters = s.toCharArray();
        int n = letters.length;
        for (int start = 0; start < n; start += 2 * k) {
            // The flipped stretch stops after k letters, or at the string's end if that comes first.
            int end = Math.min(start + k, n);
            int left = start, right = end - 1;
            while (left < right) {
                char first = letters[left], last = letters[right];
                letters[left] = last;
                letters[right] = first;
                left++;
                right--;
            }
        }
        return new String(letters);
    }
}
