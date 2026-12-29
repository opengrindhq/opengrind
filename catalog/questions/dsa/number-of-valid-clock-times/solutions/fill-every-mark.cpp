#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countTime(string time) {
        vector<string> fills = {""};
        for (char ch : time) {
            string choices = ch == '?' ? "0123456789" : string(1, ch);
            vector<string> longer;
            for (const string& fill : fills) {
                for (char choice : choices) {
                    longer.push_back(fill + choice);
                }
            }
            fills = longer;
        }

        int total = 0;
        for (const string& fill : fills) {
            int hour = stoi(fill.substr(0, 2));
            int minute = stoi(fill.substr(3));
            if (hour <= 23 && minute <= 59) {
                total++;
            }
        }
        return total;
    }
};
