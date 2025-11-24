import ForceGraph from "//js//force-graph.min.js";

export function renderGraph(nodes) {
    const container = document.getElementById('graph-container');
    const graphData = {
        nodes: nodes.map(n => ({ id: n.id, name: n.label, type: n.type })),
        links: [] // You can extend this to show relationships later
    };

    const Graph = ForceGraph()(container)
        .graphData(graphData)
        .nodeId('id')
        .nodeLabel(node => `${node.name} (${node.type || 'n/a'})`)
        .nodeAutoColorBy('type')
        .linkDirectionalParticles(2)
        .linkDirectionalParticleSpeed(0.005)
        .backgroundColor('#ffffff')
        .width(container.offsetWidth)
        .height(container.offsetHeight);
}
