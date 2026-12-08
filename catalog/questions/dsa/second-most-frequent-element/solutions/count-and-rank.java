class Solution {
    public int secondMostFrequent(int[] nums) {
        Map<Integer, Long> counts = Arrays.stream(nums).boxed()
            .collect(java.util.stream.Collectors.groupingBy(x -> x, java.util.stream.Collectors.counting()));
        return counts.entrySet().stream()
            .sorted((a, b) -> {
                int c = Long.compare(b.getValue(), a.getValue());
                return c != 0 ? c : Integer.compare(a.getKey(), b.getKey());
            })
            .skip(1).findFirst().get().getKey();
    }
}
