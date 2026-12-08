#include <vector>
using namespace std;

class Solution {
public:
    bool canVisitAllRooms(vector<vector<int>>& rooms) {
        vector<bool> entered(rooms.size(), false);
        vector<int> stack = {0};
        entered[0] = true;
        int count = 1;
        while (!stack.empty()) {
            int room = stack.back();
            stack.pop_back();
            for (int key : rooms[room]) {
                if (!entered[key]) {
                    entered[key] = true;
                    count++;
                    stack.push_back(key);
                }
            }
        }
        return count == (int)rooms.size();
    }
};
