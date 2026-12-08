class Solution {
    public List<List<String>> mostPopularCreator(String[] creators, String[] ids, int[] views) {
        Map<String, Long> total = new HashMap<>();
        // For each creator, the index of their best video: most views, then the smallest id.
        Map<String, Integer> bestIndex = new HashMap<>();
        for (int i = 0; i < creators.length; i++) {
            total.merge(creators[i], (long) views[i], Long::sum);
            Integer b = bestIndex.get(creators[i]);
            if (b == null || views[i] > views[b] || (views[i] == views[b] && ids[i].compareTo(ids[b]) < 0)) {
                bestIndex.put(creators[i], i);
            }
        }
        long top = 0;
        for (long t : total.values()) top = Math.max(top, t);
        List<List<String>> answer = new ArrayList<>();
        for (Map.Entry<String, Long> entry : total.entrySet()) {
            if (entry.getValue() == top) {
                answer.add(Arrays.asList(entry.getKey(), ids[bestIndex.get(entry.getKey())]));
            }
        }
        return answer;
    }
}
