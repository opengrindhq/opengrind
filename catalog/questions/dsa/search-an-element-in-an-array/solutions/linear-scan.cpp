#include <vector>
using namespace std;

class Solution {
public:
    vector<int> checkPresence(vector<int>& arr, vector<int>& queries) {
        vector<int> out;
        for (int x : queries) {
            int found = 0;
            for (int v : arr) {
                if (v == x) {
                    found = 1;
                    break;
                }
            }
            out.push_back(found);
        }
        return out;
    }
};
