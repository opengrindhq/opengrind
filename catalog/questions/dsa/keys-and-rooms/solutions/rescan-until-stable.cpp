#include <vector>
using namespace std;

class Solution {
public:
    bool canVisitAllRooms(vector<vector<int>>& rooms) {
        int n = rooms.size();
        vector<bool> entered(n, false);
        entered[0] = true;
        int count = 1;
        bool changed = true;
        while (changed) {
            changed = false;
            for (int room = 0; room < n; room++) {
                if (entered[room]) {
                    for (int key : rooms[room]) {
                        if (!entered[key]) {
                            entered[key] = true;
                            count++;
                            changed = true;
                        }
                    }
                }
            }
        }
        return count == n;
    }
};
