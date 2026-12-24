import java.util.*;

class Solution {
    public String removeDuplicateLetters(String s) {
        TreeSet<Character> letters = new TreeSet<>();
        for (int i = 0; i < s.length(); i++) {
            letters.add(s.charAt(i));
        }
        char[] candidate = new char[letters.size()];
        int size = 0;
        for (char ch : letters) {
            candidate[size++] = ch;
        }
        do {
            StringBuilder found = new StringBuilder(); // the start of the candidate that we have met so far, in order
            List<Integer> spots = new ArrayList<>();   // where in s each of those letters stands
            for (int i = 0; i < s.length(); i++) {
                if (found.length() < candidate.length && s.charAt(i) == candidate[found.length()]) {
                    found.append(s.charAt(i));
                    spots.add(i);
                }
            }
            if (found.length() == candidate.length) {
                return new String(candidate);
            }
        } while (nextOrder(candidate));
        return "";
    }

    // Rearranges the letters into the next order in the dictionary. False when this was the last one.
    private boolean nextOrder(char[] a) {
        int i = a.length - 2;
        while (i >= 0 && a[i] >= a[i + 1]) i--;
        if (i < 0) return false;
        int j = a.length - 1;
        while (a[j] <= a[i]) j--;
        swap(a, i, j);
        for (int l = i + 1, r = a.length - 1; l < r; l++, r--) {
            swap(a, l, r);
        }
        return true;
    }

    private void swap(char[] a, int i, int j) {
        char held = a[i];
        a[i] = a[j];
        a[j] = held;
    }
}
