class Solution {
    public String reverseStr(String s, int k) {
        char[] letters = s.toCharArray();
        for (int start = 0; start < letters.length; start += 2 * k) {
            int left = start;
            int right = Math.min(start + k, letters.length) - 1;
            while (left < right) {
                char tmp = letters[left];
                letters[left] = letters[right];
                letters[right] = tmp;
                left++;
                right--;
            }
        }
        return new String(letters);
    }
}
