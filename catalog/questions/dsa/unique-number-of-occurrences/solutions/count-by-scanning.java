class Solution {
    public boolean uniqueOccurrences(int[] arr) {
        Set<Integer> distinct = new HashSet<>();
        for (int value : arr) {
            distinct.add(value);
        }
        List<Integer> counts = new ArrayList<>();
        for (int value : distinct) {
            int count = 0;
            for (int other : arr) {  // reads the whole list
                if (other == value) {
                    count++;
                }
            }
            counts.add(count);
        }
        return new HashSet<>(counts).size() == counts.size();
    }
}
