#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool areNumbersAscending(string s) {
        stringstream tokens(s);
        string token;
        vector<int> numbers;
        while (getline(tokens, token, ' ')) {
            if (token[0] >= '0' && token[0] <= '9') {
                numbers.push_back(stoi(token));
            }
        }
        for (int i = 1; i < (int)numbers.size(); i++) {
            int value = numbers[i];
            int before = numbers[i - 1];
            if (value <= before) return false;
        }
        return true;
    }
};
