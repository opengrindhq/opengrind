#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int finalValueAfterOperations(vector<string>& operations) {
        int x = 0;
        for (const string& op : operations) {
            x += op.find('+') != string::npos ? 1 : -1;
        }
        return x;
    }
};
