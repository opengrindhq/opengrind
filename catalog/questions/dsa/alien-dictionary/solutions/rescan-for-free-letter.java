import java.util.*;

class Solution {
    public String alienOrder(String[] words, int k) {
        List<Character> letters = new ArrayList<>();
        for (int n = 0; n < k; n++) letters.add((char) ('a' + n));
        List<String> arrows = new ArrayList<>(); // "xy": x comes before y, each fact once
        for (int w = 0; w + 1 < words.length; w++) {
            String first = words[w], second = words[w + 1];
            boolean differs = false;
            for (int i = 0; i < first.length() && i < second.length(); i++) {
                char x = first.charAt(i), y = second.charAt(i);
                if (x != y) {
                    // The first letters that differ decide. The rest of the two words says nothing.
                    String arrow = "" + x + y;
                    if (!arrows.contains(arrow)) arrows.add(arrow);
                    differs = true;
                    break;
                }
            }
            if (!differs && first.length() > second.length()) {
                return ""; // a word comes after a shorter word it starts with: no order can fix that
            }
        }
        StringBuilder order = new StringBuilder();
        while (order.length() < k) {
            Character free = null;
            for (char c : letters) {
                if (order.indexOf(String.valueOf(c)) >= 0) continue;
                // c is free when no arrow reaches it from a letter not yet placed
                boolean held = false;
                for (String arrow : arrows) {
                    if (arrow.charAt(1) == c && order.indexOf(String.valueOf(arrow.charAt(0))) < 0) {
                        held = true;
                        break;
                    }
                }
                if (!held) {
                    free = c;
                    break;
                }
            }
            if (free == null) return "";
            order.append(free);
        }
        return order.toString();
    }
}
