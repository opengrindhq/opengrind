class Solution {
    public List<String> shiftTimeline(String[] names, int[] starts, int[] ends) {
        TreeSet<Integer> breaks = new TreeSet<>();
        for (int s : starts) breaks.add(s);
        for (int e : ends) breaks.add(e);
        List<Integer> times = new ArrayList<>(breaks);
        List<String> out = new ArrayList<>();
        for (int idx = 0; idx + 1 < times.size(); idx++) {
            int t = times.get(idx);
            int nxt = times.get(idx + 1);
            List<Integer> covering = new ArrayList<>();
            for (int i = 0; i < names.length; i++) {
                if (starts[i] <= t && nxt <= ends[i]) covering.add(i);
            }
            if (!covering.isEmpty()) {
                List<String> working = new ArrayList<>();
                for (int i : covering) working.add(names[i]);
                Collections.sort(working);
                out.add(t + " " + nxt + " " + String.join(",", working));
            }
        }
        return out;
    }
}
