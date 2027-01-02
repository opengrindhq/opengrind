#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string kthLuckyNumber(int k) {
        vector<string> lucky = {""};  // place 1 holds the empty start
        size_t place = 1;
        while (lucky.size() <= (size_t)k) {
            string parent = lucky[place - 1];
            lucky.push_back(parent + "4");
            lucky.push_back(parent + "7");
            place++;
        }
        return lucky[k];
    }
};
