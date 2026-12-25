class Solution {
    public boolean isPathCrossing(String path) {
        int x = 0, y = 0;
        List<int[]> visited = new ArrayList<>();
        visited.add(new int[]{0, 0});
        for (char move : path.toCharArray()) {
            if (move == 'N') y++;
            else if (move == 'S') y--;
            else if (move == 'E') x++;
            else x--;
            for (int j = 0; j < visited.size(); j++) {
                if (visited.get(j)[0] == x && visited.get(j)[1] == y) return true;
            }
            visited.add(new int[]{x, y});
        }
        return false;
    }
}
