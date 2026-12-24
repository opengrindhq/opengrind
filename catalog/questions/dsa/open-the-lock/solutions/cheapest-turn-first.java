class Solution {
    record Entry(int cost, String code) {}

    public int openLock(String[] deadends, String target) {
        Set<String> blocked = new HashSet<>(Arrays.asList(deadends));
        if (blocked.contains("0000")) return -1;
        Map<String, Integer> best = new HashMap<>();
        PriorityQueue<Entry> heap = new PriorityQueue<>((a, b) -> Integer.compare(a.cost(), b.cost()));
        best.put("0000", 0);
        heap.add(new Entry(0, "0000"));
        while (!heap.isEmpty()) {
            Entry top = heap.poll();
            int cost = top.cost();
            String code = top.code();
            if (code.equals(target)) return cost;
            if (cost > best.get(code)) continue;  // a cheaper route to this code was already found
            for (int wheel = 0; wheel < 4; wheel++) {
                int digit = code.charAt(wheel) - '0';
                for (int step : new int[]{1, 9}) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                    String nxt = code.substring(0, wheel) + (digit + step) % 10 + code.substring(wheel + 1);
                    if (blocked.contains(nxt)) continue;
                    if (cost + 1 < best.getOrDefault(nxt, Integer.MAX_VALUE)) {
                        best.put(nxt, cost + 1);
                        heap.add(new Entry(cost + 1, nxt));
                    }
                }
            }
        }
        return -1;
    }
}
