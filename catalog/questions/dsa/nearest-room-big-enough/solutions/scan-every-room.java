class Solution {
    public int[] closestRoom(int[][] rooms, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int preferred = queries[q][0], need = queries[q][1];
            int answer = -1, bestDist = -1;
            for (int[] room : rooms) {
                int roomId = room[0], size = room[1];
                if (size >= need) {
                    int dist = Math.abs(roomId - preferred);
                    if (answer == -1 || dist < bestDist || (dist == bestDist && roomId < answer)) {
                        answer = roomId;
                        bestDist = dist;
                    }
                }
            }
            answers[q] = answer;
        }
        return answers;
    }
}
