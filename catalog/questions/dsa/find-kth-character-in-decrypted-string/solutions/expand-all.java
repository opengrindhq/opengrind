import java.util.*;

class Solution {
    public char kthCharacter(String s, long k) {
        List<String> parts = new ArrayList<>();
        int i = 0, n = s.length();
        while (i < n) {
            int j = i;
            while (j < n && Character.isLetter(s.charAt(j))) j++;
            int e = j;
            while (e < n && Character.isDigit(s.charAt(e))) e++;
            String letters = s.substring(i, j);
            long count = Long.parseLong(s.substring(j, e));
            StringBuilder part = new StringBuilder();
            for (long copy = 0; copy < count; copy++) part.append(letters);
            parts.add(part.toString());
            i = e;
        }
        String text = String.join("", parts);
        return text.charAt((int) (k - 1));
    }
}
