function rebuildAddress(s) {
    const protocol = s.startsWith("http") ? "http" : "ftp";
    const rest = s.slice(protocol.length);
    const cut = rest.indexOf("ru", 1);
    const domain = rest.slice(0, cut);
    const context = rest.slice(cut + 2);
    let address = protocol + "://" + domain + ".ru";
    if (context.length > 0) address += "/" + context;
    return address;
}
