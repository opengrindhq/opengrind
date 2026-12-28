class Solution {
    public List<List<String>> mostPopularCreator(String[] creators, String[] ids, int[] views) {
        Map<String, Long> total = new HashMap<>();
        Map<String, Integer> best = new HashMap<>(); // creator -> index of their best video
        for (int i = 0; i < creators.length; i++) {
            String creator = creators[i];
            long before = total.getOrDefault(creator, 0L);
            total.put(creator, before + views[i]);
            best.putIfAbsent(creator, i);
            int old = best.get(creator);
            // More views win. On equal views, the smaller id wins.
            if (views[i] > views[old] || (views[i] == views[old] && ids[i].compareTo(ids[old]) < 0)) {
                best.put(creator, i);
            }
        }
        long top = 0;
        for (long viewsSum : total.values()) top = Math.max(top, viewsSum);
        List<List<String>> answer = new ArrayList<>();
        for (Map.Entry<String, Long> entry : total.entrySet()) {
            String name = entry.getKey();
            long viewsSum = entry.getValue();
            int video = best.get(name);
            if (viewsSum == top) answer.add(Arrays.asList(name, ids[video]));
        }
        return answer;
    }
}
