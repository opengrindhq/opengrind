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
        Map<Character, List<Character>> after = new HashMap<>(); // the letters each one must come before
        Map<Character, Integer> waiting = new HashMap<>(); // how many letters must still come before each one
        for (char c : letters) {
            after.put(c, new ArrayList<>());
            waiting.put(c, 0);
        }
        for (String arrow : arrows) {
            char x = arrow.charAt(0), y = arrow.charAt(1);
            after.get(x).add(y);
            waiting.put(y, waiting.get(y) + 1);
        }
        Deque<Character> ready = new ArrayDeque<>();
        for (char c : letters) {
            if (waiting.get(c) == 0) ready.push(c);
        }
        StringBuilder order = new StringBuilder();
        while (!ready.isEmpty()) {
            char placed = ready.pop();
            order.append(placed);
            for (char later : after.get(placed)) {
                waiting.put(later, waiting.get(later) - 1);
                if (waiting.get(later) == 0) ready.push(later);
            }
        }
        return order.length() == k ? order.toString() : "";
    }
}
