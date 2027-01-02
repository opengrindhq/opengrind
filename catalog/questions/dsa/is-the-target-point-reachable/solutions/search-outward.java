import java.util.*;

class Solution {
    public boolean isReachable(int targetX, int targetY) {
        List<Long> target = List.of((long) targetX, (long) targetY);
        long limit = 2L * Math.max(targetX, targetY);
        Set<List<Long>> reached = new HashSet<>();
        reached.add(List.of(1L, 1L));
        List<List<Long>> wave = new ArrayList<>(reached);
        while (!wave.isEmpty() && !reached.contains(target)) {
            List<List<Long>> nextWave = new ArrayList<>();
            for (List<Long> from : wave) {
                long x = from.get(0);
                long y = from.get(1);
                long[][] points = {{x, y - x}, {x - y, y}, {2 * x, y}, {x, 2 * y}};
                for (long[] point : points) {
                    boolean inside = Math.min(point[0], point[1]) >= 1 && Math.max(point[0], point[1]) <= limit;
                    if (inside && reached.add(List.of(point[0], point[1]))) {
                        nextWave.add(List.of(point[0], point[1]));
                    }
                }
            }
            wave = nextWave;
        }
        return reached.contains(target);
    }
}
