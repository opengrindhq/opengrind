#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string convertDateToBinary(string date) {
        vector<int> places = {2048, 1024, 512, 256, 128, 64, 32, 16, 8, 4, 2, 1};
        vector<string> parts = {date.substr(0, 4), date.substr(5, 2), date.substr(8, 2)};
        string answer;
        for (const string& part : parts) {
            int rest = stoi(part);
            string digits;
            for (int place : places) {
                if (rest >= place) {
                    digits += '1';
                    rest -= place;
                } else {
                    digits += '0';
                }
            }
            int zeros = digits.find('1');  // how many zeros stand in front
            if (!answer.empty()) {
                answer += '-';
            }
            answer += digits.substr(zeros);
        }
        return answer;
    }
};
