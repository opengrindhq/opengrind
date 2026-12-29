import java.util.Arrays;

class Solution {
    public int minOperationsToSort(String s) {
        final long mod = 1_000_000_007L;
        char[] letters = s.toCharArray();
        char[] goal = s.toCharArray();
        Arrays.sort(goal);
        long moves = 0;
        while (!Arrays.equals(letters, goal)) {
            int i = letters.length - 1;
            while (letters[i] >= letters[i - 1]) i--; // the last drop: a letter smaller than the one just before it
            char high = letters[i - 1];
            int j = i;
            while (j + 1 < letters.length && letters[j + 1] < high) j++; // the last letter of the stretch smaller than high
            letters[i - 1] = letters[j];
            letters[j] = high;
            for (int left = i, right = letters.length - 1; left < right; left++, right--) {
                char held = letters[left];
                letters[left] = letters[right];
                letters[right] = held;
            }
            moves++;
        }
        return (int) (moves % mod);
    }
}
