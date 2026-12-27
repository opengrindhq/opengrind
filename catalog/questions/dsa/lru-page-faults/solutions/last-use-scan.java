class Solution {
    public int lruPageFaults(int[] pages, int capacity) {
        Map<Integer, Integer> lastUsed = new HashMap<>(); // page in memory -> position of its last request
        int faults = 0;
        for (int i = 0; i < pages.length; i++) {
            int page = pages[i];
            if (!lastUsed.containsKey(page)) {
                faults++;
                if (lastUsed.size() == capacity) {
                    int oldest = -1;
                    int oldestUse = i;
                    for (Map.Entry<Integer, Integer> entry : lastUsed.entrySet()) {
                        if (entry.getValue() < oldestUse) {
                            oldest = entry.getKey();
                            oldestUse = entry.getValue();
                        }
                    }
                    lastUsed.remove(oldest);
                }
            }
            lastUsed.put(page, i);
        }
        return faults;
    }
}
