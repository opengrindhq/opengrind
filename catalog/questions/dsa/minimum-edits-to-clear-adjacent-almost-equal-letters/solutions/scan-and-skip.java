class Solution {
    public int removeAlmostEqualCharacters(String word) {
        int count = 0;
        int i = 1;
        while (i < word.length()) {
            char left = word.charAt(i - 1), right = word.charAt(i);
            int gap = Math.abs(right - left);
            if (gap <= 1) {
                // Change the right letter to one that clashes with neither neighbor. That settles the pair
                // after it too, so the next pair to check starts at the untouched letter beyond.
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        return count;
    }
}
