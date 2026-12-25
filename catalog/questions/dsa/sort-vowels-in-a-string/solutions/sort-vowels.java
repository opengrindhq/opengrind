import java.util.*;

class Solution {
    public String sortVowels(String s) {
        String vowels = "AEIOUaeiou";
        List<Integer> slots = new ArrayList<>();  // the positions that hold a vowel
        List<Character> found = new ArrayList<>();  // the vowel at each of those positions
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (vowels.indexOf(ch) >= 0) {
                slots.add(i);
                found.add(ch);
            }
        }
        List<Character> values = new ArrayList<>(found);
        Collections.sort(values);  // by character code, so uppercase comes first
        char[] chars = s.toCharArray();
        for (int k = 0; k < slots.size(); k++) {
            chars[slots.get(k)] = values.get(k);
        }
        return new String(chars);
    }
}
