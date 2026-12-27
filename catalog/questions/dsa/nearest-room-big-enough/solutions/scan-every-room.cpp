#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> closestRoom(vector<vector<int>>& rooms, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            int preferred = query[0], need = query[1];
            int answer = -1, bestDist = -1;
            for (auto& room : rooms) {
                int roomId = room[0], size = room[1];
                if (size >= need) {
                    int dist = abs(roomId - preferred);
                    if (answer == -1 || dist < bestDist || (dist == bestDist && roomId < answer)) {
                        answer = roomId;
                        bestDist = dist;
                    }
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }
};
