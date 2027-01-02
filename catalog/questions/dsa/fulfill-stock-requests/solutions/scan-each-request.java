class Solution {
    public boolean[] fulfillRequests(String[] items, int[] counts, String[] requests) {
        int[] stock = counts.clone();
        boolean[] result = new boolean[requests.length];
        for (int j = 0; j < requests.length; j++) {
            String name = requests[j];
            boolean found = false;
            for (int i = 0; i < items.length; i++) {
                if (items[i].equals(name) && stock[i] > 0) {
                    stock[i]--;
                    found = true;
                    break;
                }
            }
            result[j] = found;
        }
        return result;
    }
}
