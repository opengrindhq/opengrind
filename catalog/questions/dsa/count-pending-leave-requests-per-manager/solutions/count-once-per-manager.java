class Solution {
    public String[] countPending(String[] managers, String[] statuses) {
        Map<String, Integer> counts = new TreeMap<>();
        for (int i = 0; i < managers.length; i++) {
            int add = statuses[i].equals("pending") ? 1 : 0;
            counts.merge(managers[i], add, Integer::sum);
        }
        String[] out = new String[counts.size()];
        int k = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            out[k++] = entry.getKey() + ":" + entry.getValue();
        }
        return out;
    }
}
