class Solution {
    public int lruPageFaults(int[] pages, int capacity) {
        Map<Integer, Integer> memory = new LinkedHashMap<>(16, 0.75f, true);
        int faults = 0;
        for (int page : pages) {
            if (memory.containsKey(page)) {
                memory.get(page);
            } else {
                faults++;
                if (memory.size() == capacity) {
                    int oldest = memory.keySet().iterator().next();
                    memory.remove(oldest);
                }
                memory.put(page, page);
            }
        }
        return faults;
    }
}
