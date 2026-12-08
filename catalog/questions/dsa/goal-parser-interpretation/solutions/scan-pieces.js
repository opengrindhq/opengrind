function interpret(command) {
    let out = "";
    let i = 0;
    while (i < command.length) {
        if (command[i] === "G") {
            out += "G";
            i += 1;
        } else if (command[i + 1] === ")") {
            out += "o";
            i += 2;
        } else {
            out += "al";
            i += 4;
        }
    }
    return out;
}
