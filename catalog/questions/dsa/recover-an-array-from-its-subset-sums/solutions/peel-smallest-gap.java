class Solution {
    public int[] recoverArray(int n, int[] sums) {
        long[] current = new long[sums.length];
        for (int i = 0; i < sums.length; i++) current[i] = sums[i];
        Arrays.sort(current);
        int[] answer = new int[n];
        for (int step = 0; step < n; step++) {
            // The smallest gap between neighbouring sums is the size of one entry.
            long d = current[1] - current[0];
            Map<Long, Integer> counts = new HashMap<>();
            for (long s : current) counts.merge(s, 1, Integer::sum);
            List<Long> kept = new ArrayList<>();
            List<Long> shifted = new ArrayList<>();
            for (long s : current) {
                if (counts.getOrDefault(s, 0) == 0) continue;
                counts.put(s, counts.get(s) - 1);
                counts.put(s + d, counts.getOrDefault(s + d, 0) - 1);
                kept.add(s);
                shifted.add(s + d);
            }
            List<Long> next;
            if (kept.contains(0L)) {
                answer[step] = (int) d;
                next = kept;
            } else {
                answer[step] = (int) -d;
                next = shifted;
            }
            current = new long[next.size()];
            for (int i = 0; i < next.size(); i++) current[i] = next.get(i);
        }
        return answer;
    }
}
