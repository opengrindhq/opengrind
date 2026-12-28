#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string electionOutcome(string queue) {
        int n = queue.size();
        string aRow = queue, bRow = queue; // only the A supporters, only the B supporters
        vector<string> outcome(n);
        vector<int> waiting;
        for (int i = 0; i < n; i++) {
            if (queue[i] == 'B') aRow[i] = '-';
            if (queue[i] == 'A') bRow[i] = '-';
            outcome[i] = string(1, queue[i]);
            if (queue[i] == '-') waiting.push_back(i);
        }
        int second = 0;
        while (!waiting.empty() && second < n - 1) {
            second++;
            aRow = aRow.substr(1) + "-";        // every A supporter moves one place left
            bRow = "-" + bRow.substr(0, n - 1); // every B supporter moves one place right
            vector<int> still;
            for (int i : waiting) {
                bool aHere = aRow[i] == 'A';
                bool bHere = bRow[i] == 'B';
                if (aHere && bHere) outcome[i] = "tie";
                else if (aHere) outcome[i] = "A";
                else if (bHere) outcome[i] = "B";
                else still.push_back(i);
            }
            waiting = still;
        }
        int a = 0, b = 0;
        for (const string& result : outcome) {
            if (result == "A") a++;
            else if (result == "B") b++;
        }
        if (a > b) return "A";
        if (b > a) return "B";
        return "TIE";
    }
};
