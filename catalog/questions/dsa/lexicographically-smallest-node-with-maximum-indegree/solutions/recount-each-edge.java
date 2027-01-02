class Solution {
    public String smallestMaxIndegreeNode(String[][] edges) {
        String best = "";
        int bestCount = 0;
        for (String[] edge : edges) {
            String target = edge[1];
            int indegree = 0;
            for (String[] other : edges) { // read every edge again, just for this target
                String end = other[1];
                if (end.equals(target)) indegree++;
            }
            if (indegree > bestCount || (indegree == bestCount && target.compareTo(best) < 0)) {
                best = target;
                bestCount = indegree;
            }
        }
        return best;
    }
}
