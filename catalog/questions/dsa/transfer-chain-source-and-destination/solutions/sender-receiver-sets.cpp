#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> transferChainEnds(vector<vector<int>>& transfers) {
        set<int> senders, receivers;
        for (auto& t : transfers) {
            senders.insert(t[0]);
            receivers.insert(t[1]);
        }
        int start = -1, end = -1;
        for (int s : senders)
            if (!receivers.count(s)) start = s;
        for (int r : receivers)
            if (!senders.count(r)) end = r;
        return {start, end};
    }
};
