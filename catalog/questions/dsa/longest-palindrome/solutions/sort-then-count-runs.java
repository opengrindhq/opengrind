import java.util.Arrays;

class Solution {
    public int longestPalindrome(String s) {
        char[] letters = s.toCharArray();
        Arrays.sort(letters);
        int total = 0;
        boolean hasOdd = false;
        int i = 0;
        while (i < letters.length) {
            char letter = letters[i];
            int j = i;
            while (j < letters.length && letters[j] == letter) j++;
            int count = j - i;
            int spare = count % 2;  // 1 when one copy is left without a partner
            int used = count - spare;
            total += used;
            if (spare == 1) hasOdd = true;
            i = j;
        }
        return hasOdd ? total + 1 : total;
    }
}
