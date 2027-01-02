class Solution {
    public boolean[] fulfillRequests(String[] items, int[] counts, String[] requests) {
        HashMap<String, Integer> stock = new HashMap<>();
        for (int i = 0; i < items.length; i++) {
            stock.put(items[i], counts[i]);
        }
        boolean[] result = new boolean[requests.length];
        for (int j = 0; j < requests.length; j++) {
            String name = requests[j];
            int left = stock.getOrDefault(name, 0);
            if (left > 0) {
                stock.put(name, left - 1);
                result[j] = true;
            }
        }
        return result;
    }
}
