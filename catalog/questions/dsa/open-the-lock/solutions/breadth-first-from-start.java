class Solution {
    public int openLock(String[] deadends, String target) {
        Set<String> blocked = new HashSet<>(Arrays.asList(deadends));
        if (blocked.contains("0000")) return -1;
        Map<String, Integer> turns = new HashMap<>();
        ArrayDeque<String> queue = new ArrayDeque<>();
        turns.put("0000", 0);
        queue.add("0000");
        while (!queue.isEmpty()) {
            String code = queue.poll();
            if (code.equals(target)) return turns.get(code);
            for (int wheel = 0; wheel < 4; wheel++) {
                for (int step : new int[]{1, 9}) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                    char[] digits = code.toCharArray();
                    digits[wheel] = (char) ('0' + (digits[wheel] - '0' + step) % 10);
                    String next = new String(digits);
                    if (turns.containsKey(next) || blocked.contains(next)) continue;
                    turns.put(next, turns.get(code) + 1);
                    queue.add(next);
                }
            }
        }
        return -1;
    }
}
