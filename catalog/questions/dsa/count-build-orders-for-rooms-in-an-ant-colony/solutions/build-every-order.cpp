#include <vector>
using namespace std;

class Solution {
    vector<char> built;
    vector<int> order;
    long long ways = 0;

    void build(const vector<int>& prevRoom) {
        int n = prevRoom.size();
        if ((int)order.size() == n) {
            long long number = ways + 1;  // one more finished order
            ways = number;
            return;
        }
        for (int room = 1; room < n; room++) {
            // A room is ready once the room it is joined to is built.
            if (!built[room] && built[prevRoom[room]]) {
                built[room] = true;
                order.push_back(room);
                build(prevRoom);
                order.pop_back();
                built[room] = false;
            }
        }
    }

public:
    int waysToBuildRooms(vector<int>& prevRoom) {
        const long long MOD = 1000000007LL;
        built.assign(prevRoom.size(), false);
        built[0] = true;
        order = {0};
        ways = 0;
        build(prevRoom);
        return (int)(ways % MOD);
    }
};
