class Solution {
    public long calculateScore(String s) {
        List<Deque<Integer>> waiting = new ArrayList<>();
        for (int k = 0; k < 26; k++) {
            waiting.add(new ArrayDeque<>());
        }
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            int mirror = 25 - letter;
            if (!waiting.get(mirror).isEmpty()) {
                total += i - waiting.get(mirror).pop();
            } else {
                waiting.get(letter).push(i);
            }
        }
        return total;
    }
}
